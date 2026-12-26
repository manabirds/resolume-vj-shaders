/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Volumetric neon portal frames pulse synchronously with festival stage audio beats, projecting glowing laser ribbons into deep space.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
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
      "NAME": "uGateCount",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
#define PI 3.14159265359

vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    vec2 p = abs(uv);
    float maxCoord = max(p.x, p.y);
    
    float beat = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float colAcc = 0.0;
    
    vec3 col = vec3(0.0);
    for (float i = 1.0; i <= 6.0; i++) {
        if (i <= uGateCount) {
            float gateSize = 0.15 * i + 0.03 * sin(t + i) * (1.0 + beat);
            float d = abs(maxCoord - gateSize);
            float edge = fwidth(d);
            float line = smoothstep(0.015 + edge, 0.002, d);
            
            vec3 gateCol = vec3(1.0, 0.1, 0.6);
            if (mod(i, 2.0) == 0.0) gateCol = vec3(0.0, 0.9, 1.0);
            
            col += gateCol * line * uGlow;
        }
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
