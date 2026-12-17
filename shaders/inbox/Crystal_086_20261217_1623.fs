/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
    
    vec2 p = uv * 4.0;
    float d = length(p);
    vec2 N = normalize(p + vec2(sin(p.y * 3.0 + t), cos(p.x * 3.0 + t)));
    
    float r = sin(dot(N, vec2(1.0, 0.0)) * 5.0 + t);
    float g = sin(dot(N, vec2(1.0, 0.0)) * 5.0 + t + uDispersion * 10.0);
    float b = sin(dot(N, vec2(1.0, 0.0)) * 5.0 + t + uDispersion * 20.0);
    
    vec3 col = vec3(r, g, b) * 0.5 + 0.5;
    float caustic = pow(clamp(sin(p.x * 5.0 + p.y * 5.0 + t), 0.0, 1.0), 5.0);
    col += vec3(caustic);
    
    float mask = smoothstep(1.5, 0.2, d);
    col *= mask;
    
    float luma = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
