/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Simulated dual-axis ILDA galvanometer laser scan wings draw mirrored geometric shapes with hot vertex glow.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uSpread",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 1.8
    },
    {
      "NAME": "uDwell",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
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
    uv.x = abs(uv.x);
    uv *= uSpread;
    
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float bassMod = pow(clamp(audioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 5; i++) {
        float fi = float(i);
        float ang = t + fi * 0.5;
        vec2 a = vec2(0.1, 0.0);
        vec2 b = vec2(0.5 + 0.2 * sin(ang), 0.3 * cos(ang * 0.7));
        
        float d = sdSegment(uv, a, b);
        float lineIntensity = smoothstep(0.01, 0.0, d);
        float dwellPoint = exp(-length(uv - b) * 20.0) * uDwell;
        
        col += vec3(0.0, 0.9, 1.0) * lineIntensity * uGlow;
        col += vec3(1.0) * dwellPoint * (1.0 + bassMod);
    }
    
    col = col / (1.0 + col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
