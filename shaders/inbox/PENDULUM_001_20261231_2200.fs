/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polyrhythmic pendulum orbs swing from top anchor points in complex harmonic interference patterns.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uOrbCount",
      "TYPE": "float",
      "DEFAULT": 14.0,
      "MIN": 6.0,
      "MAX": 20.0
    },
    {
      "NAME": "uDetune",
      "TYPE": "float",
      "DEFAULT": 0.18,
      "MIN": 0.0,
      "MAX": 0.6
    },
    {
      "NAME": "uOrbSize",
      "TYPE": "float",
      "DEFAULT": 0.022,
      "MIN": 0.008,
      "MAX": 0.05
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
float sdSegment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec3 col = vec3(0.0);
    float audioMod = pow(clamp(audioMed, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 20; i++) {
        if (float(i) >= uOrbCount) continue;
        float fi = float(i);
        float freq = 1.2 + fi * uDetune;
        float angle = 0.6 * sin(t * freq + fi * 0.3) * (1.0 + 0.2 * audioMod);
        
        vec2 pivot = vec2(-0.7 + fi * (1.4 / max(uOrbCount - 1.0, 1.0)), 0.6);
        float length_rod = 0.8;
        vec2 orbPos = pivot + length_rod * vec2(sin(angle), -cos(angle));
        
        float dThread = sdSegment(uv, pivot, orbPos);
        float threadGlow = smoothstep(0.003, 0.0, dThread);
        
        float dOrb = length(uv - orbPos) - uOrbSize;
        float orbGlow = smoothstep(0.01, 0.0, dOrb);
        
        vec3 orbColor = mix(vec3(0.0, 0.8, 1.0), vec3(0.7, 0.2, 1.0), fi / max(uOrbCount, 1.0));
        col += vec3(0.2, 0.5, 0.8) * threadGlow * 0.6;
        col += (orbColor + vec3(audioMod)) * orbGlow * 1.5;
    }
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
