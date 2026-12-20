/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uPrimaryColor", "TYPE": "color", "DEFAULT": [0.1, 0.8, 1.0, 1.0] }, { "NAME": "uAccentColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.6, 1.0] } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (3.14159265 / 4.0);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float aSeg = 3.14159265 * 2.0 / uDensity;
    a = mod(a, aSeg) - aSeg * 0.5;
    vec2 p = vec2(cos(a), sin(a)) * r;
    
    float tunnel = sin(1.0 / (r + 0.05) + t * 2.0);
    float poly = abs(p.x) + abs(p.y) - (0.3 + 0.1 * sin(t + r * 4.0));
    
    vec3 col = vec3(0.0);
    float pattern = smoothstep(0.02, 0.0, abs(poly));
    pattern += smoothstep(0.05, 0.0, abs(tunnel)) * 0.5;
    
    vec3 tint = mix(uPrimaryColor.rgb, uAccentColor.rgb, 0.5 + 0.5 * sin(r * 10.0 - t));
    col = tint * pattern * uGlow * (1.0 + audioHigh * 1.5);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
