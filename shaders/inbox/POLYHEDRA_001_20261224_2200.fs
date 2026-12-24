/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested 3D Platonic solids laser projection with vertex flares.",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0},
    {"NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 3.0},
    {"NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.002, "MAX": 0.03},
    {"NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0},
    {"NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float t = mod(TIME * uSpeed * 0.5, 8.0) / 8.0 * 6.2831853;
    float kick = shapeAudio(uAudioLow);
    
    // Analytic pseudo-3D wireframe projection
    float ang = t * uRotSpeed;
    mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
    vec2 p = rot * uv;
    
    float d = abs(p.x) + abs(p.y) - (0.4 + kick * 0.1);
    float line = smoothstep(uLineWidth + 0.005, uLineWidth, abs(d));
    
    vec3 col = vec3(0.0, 0.9, 1.0) * line * uGlow +
               vec3(1.0, 0.3, 0.8) * smoothstep(0.05, 0.0, length(p) - 0.4) * uVertexFlare;
               
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
