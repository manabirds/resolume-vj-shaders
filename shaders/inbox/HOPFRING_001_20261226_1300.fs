/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Linked great circles of a 4D Hopf fibration project into a stereographic glowing torus halo that surrounds an unblemished pitch-black logo cavity.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.38,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.6,
      "MAX": 1.6
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.44,
      "MIN": 0.35,
      "MAX": 0.72
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.88,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
#define PI 3.14159265359

vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= uScale;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    vec3 col = vec3(0.0);
    
    if (r > uCenterGap) {
        for (int i = 0; i < 14; i++) {
            float fi = float(i);
            float phaseOffset = fi * (2.0 * PI / 14.0);
            float ringRadius = uCenterGap + 0.08 * fi + 0.03 * sin(t + phaseOffset);
            
            float ringDist = abs(r - ringRadius);
            float edge = fwidth(ringDist);
            float intensity = smoothstep(0.02 + edge, 0.0, ringDist);
            
            vec3 ringCol = vec3(0.0, 0.85, 1.0);
            if (mod(fi, 3.0) == 1.0) ringCol = vec3(0.6, 0.1, 0.9);
            if (mod(fi, 3.0) == 2.0) ringCol = vec3(0.9, 0.9, 1.0);
            
            float angleMod = sin(theta * 4.0 + t + phaseOffset);
            col += ringCol * intensity * uGlow * (0.6 + 0.4 * angleMod) * (1.0 + uAudioGain);
        }
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
