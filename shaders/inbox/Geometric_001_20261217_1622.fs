/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float sym = 6.2831853 / uSymmetry;
    a = mod(a, sym) - sym * 0.5;
    
    vec2 p = vec2(cos(a), sin(a)) * r;
    float tunnel = fract(1.0 / (r + 0.01) + t * 0.5);
    float line = smoothstep(0.02, 0.0, abs(sin(p.x * 20.0 + tunnel * 6.28)));
    
    vec3 col = (0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + tunnel * 3.0 + hueShift * 6.28)) * line;
    
    float luma = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
