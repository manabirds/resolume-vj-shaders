/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Lissajous parametric curves with afterglow trails on pitch-black background.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uFreqA",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 7.0
    },
    {
      "NAME": "uFreqB",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.008,
      "MIN": 0.002,
      "MAX": 0.025
    },
    {
      "NAME": "uAudioMid",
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

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec3 col = vec3(0.0);
    float minDist = 10.0;
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 48; i++) {
        float st = float(i) / 48.0 * 6.2831853;
        float curveTime = st + t;
        float delta = tCircle.x * 1.5;
        
        vec2 p = vec2(
            sin(uFreqA * curveTime + delta) * 0.4,
            sin(uFreqB * curveTime) * 0.4
        );
        
        float d = length(uv - p);
        minDist = min(minDist, d);
        
        float weight = smoothstep(uGlow * 3.0, 0.0, d);
        vec3 segmentCol = vec3(0.0, 1.0, 0.9) * (1.0 - float(i) / 48.0) + vec3(0.2, 0.9, 0.4) * (float(i) / 48.0);
        col += segmentCol * weight * (1.0 + audioBoost * 2.0);
    }
    
    float coreD = smoothstep(uGlow, 0.0, minDist);
    col += vec3(1.0, 1.0, 1.0) * coreD * (1.0 + audioBoost * 1.5);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
