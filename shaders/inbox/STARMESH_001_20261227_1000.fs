/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested star-polygon chord lattices counter-rotate cleanly around a wide pitch-black circular central safe zone with crisp vertex glow along every intersecting secant.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 1.0,
      "MAX": 5.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.01,
      "MIN": 0.002,
      "MAX": 0.04
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.35,
      "MAX": 0.7
    },
    {
      "NAME": "uVertices",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 6.0,
      "MAX": 16.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
#define TWO_PI 6.28318530718

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * TWO_PI;
    
    float theta = atan(uv.y, uv.x);
    float segmentAngle = TWO_PI / uVertices;
    float foldedTheta = abs(mod(theta + t, segmentAngle) - segmentAngle * 0.5);
    
    vec2 p = vec2(cos(foldedTheta), sin(foldedTheta)) * r * uScale;
    float d = abs(p.y - 0.5 * p.x);
    
    float audioBoost = shapeAudio(uAudioLow);
    float lattice = smoothstep(uGlow, 0.0, d) * (1.0 + 2.0 * audioBoost);
    
    vec3 col = vec3(0.0, 0.7, 1.0) * lattice;
    col += vec3(0.8, 0.2, 1.0) * smoothstep(0.5, 0.0, abs(r - 0.6));
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
