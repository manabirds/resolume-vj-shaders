/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Massive volumetric neon portal frames recede into a festival stage distance with thick glowing light borders. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uHueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 1.0,
      "MAX": 5.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "uTunnelDepth",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 12.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + uHueShift;
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProg = mod(TIME * speed * 0.15, 1.0);
    
    vec3 col = vec3(0.0);
    float bass = shapeAudio(audioBass);
    
    for (int i = 0; i < 5; i++) {
        float z = mod(float(i) * 1.2 - loopProg * 6.0 + TIME * 0.2, uTunnelDepth);
        float scaleFactor = uScale / max(z, 0.1);
        vec2 p = uv * scaleFactor;
        
        vec2 q = abs(p) - vec2(0.5);
        float d = max(q.x, q.y);
        
        float frame = smoothstep(0.02, 0.0, abs(d - 0.05) - 0.02);
        vec3 ringCol = palette(float(i) * 0.2 + loopProg);
        
        float intensity = (1.0 / (z * z + 0.2)) * (1.0 + bass * 1.5);
        col += ringCol * frame * intensity * uGlow;
    }
    
    col = acesApprox(col);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
