/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested Platonic solids laser projection overlay.",
  "TYPE": "SOURCE",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.3,
      "MAX": 2.0
    },
    {
      "NAME": "uRotSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.1,
      "MAX": 3.0
    },
    {
      "NAME": "uLineWidth",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 4.0
    },
    {
      "NAME": "uVertexFlare",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioHigh",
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
float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

float sdSegment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.125, 1.0);
    float t = loopProgress * 6.2831853;
    
    uv *= uScale;
    float kick = shapeAudio(uAudioLow);
    
    vec3 col = vec3(0.0);
    float rAngle = t * uRotSpeed;
    
    // Simplified analytic polygon frame representation
    float d1 = abs(length(uv) - (0.35 + kick * 0.05)) - 0.003 * uLineWidth;
    float d2 = abs(length(uv) - (0.25 - kick * 0.03)) - 0.002 * uLineWidth;
    
    vec2 rotUV = vec2(
        uv.x * cos(rAngle) - uv.y * sin(rAngle),
        uv.x * sin(rAngle) + uv.y * cos(rAngle)
    );
    
    float poly = abs(sin(atan(rotUV.y, rotUV.x) * 5.0 + t));
    
    float line1 = smoothstep(0.01 * uLineWidth, 0.0, d1);
    float line2 = smoothstep(0.01 * uLineWidth, 0.0, d2);
    
    col += vec3(0.0, 0.8, 1.0) * line1 * uGlow;
    col += vec3(1.0, 0.2, 0.8) * line2 * uGlow;
    col += vec3(1.0, 1.0, 1.0) * poly * 0.2 * (1.0 + kick * uVertexFlare);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = col / (col + vec3(1.0));
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
