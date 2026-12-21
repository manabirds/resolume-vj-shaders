/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sacred geometry kaleidoscope mandala",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioMed", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float audio = shapeAudio(uAudioMed);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float a = atan(uv.y, uv.x);
    float r = length(uv);
    
    float sector = 6.2831853 / uSymmetry;
    a = abs(mod(a, sector) - sector * 0.5);
    vec2 p = vec2(cos(a), sin(a)) * r * uScale;
    
    vec2 grid = abs(fract(p + vec2(sin(t), cos(t))) - 0.5);
    float line = min(grid.x, grid.y);
    float beam = smoothstep(0.04 + audio * 0.02, 0.0, line);
    
    vec3 col = vec3(0.9, 0.7, 0.2) * beam + vec3(0.1, 0.8, 0.9) * (1.0 - line);
    col *= beam;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
