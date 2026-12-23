/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Glowing Truchet tile dual-arc circuits with traveling light pulses on pitch-black background.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 2.0,
      "MAX": 24.0
    },
    {
      "NAME": "uLineWidth",
      "TYPE": "float",
      "DEFAULT": 0.06,
      "MIN": 0.01,
      "MAX": 0.18
    },
    {
      "NAME": "uMultiScale",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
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
const float PI = 3.14159265;

float hash(vec2 p) {
    return fract(sin(dot(p, vec2(7.13, 28.91))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    uv *= uScale;
    vec2 gv = fract(uv) - 0.5;
    vec2 id = floor(uv);
    
    float n = hash(id);
    if (n > 0.5) gv.x *= -1.0;
    
    vec2 arcCenterA = gv - 0.5;
    vec2 arcCenterB = gv + 0.5;
    float distA = abs(length(arcCenterA) - 0.5);
    float distB = abs(length(arcCenterB) - 0.5);
    float d = min(distA, distB);
    
    float arcSdf = smoothstep(uLineWidth, uLineWidth - 0.02, d);
    
    float angle = atan(arcCenterA.y, arcCenterA.x);
    float pulse = sin(angle * 4.0 - tCircle.x * 6.28 + n * 6.28) * 0.5 + 0.5;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    vec3 arcColor = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.2, 0.8), n);
    col += arcColor * arcSdf * (pulse * 1.5 + 0.5) * (1.0 + audioBoost * 1.5);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
