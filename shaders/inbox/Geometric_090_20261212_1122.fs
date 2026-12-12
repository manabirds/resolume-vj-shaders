/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float sym = floor(symmetry);
    a = mod(a, 6.2831853 / sym) - 3.1415926 / sym;
    
    vec2 p = vec2(cos(a), sin(a)) * r;
    float pattern = abs(sin(p.x * ringDensity + tCircle.x * 2.0) * cos(p.y * ringDensity + tCircle.y * 2.0));
    pattern = pow(pattern, 3.0) * glowWidth;
    
    float tunnel = fract(1.0 / (r + 0.05) + t * 0.159);
    float line = smoothstep(0.03, 0.0, abs(tunnel - 0.5) - 0.01);
    
    vec3 baseCol = hsv2rgb(vec3(hueShift, 0.8, 1.0)) * primaryColor.rgb;
    vec3 col = baseCol * (pattern * 2.0 + line * 1.5);
    col *= (1.0 + audioBass * pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0));
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
