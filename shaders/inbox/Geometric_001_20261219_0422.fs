/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float tLoop = mod(TIME * speed, 8.0) / 8.0;
    float angle = tLoop * 6.2831853;
    vec2 tCircle = vec2(cos(angle), sin(angle));

    float r = length(uv);
    float a = atan(uv.y, uv.x);

    float arms = uDensity;
    a = mod(a + tLoop * 3.14159, 6.2831853 / arms) - (3.14159 / arms);
    vec2 p = vec2(sin(a), cos(a)) * r;

    float depth = 1.0 / (r + 0.1) + tLoop * 4.0;
    float pattern = sin(p.x * 20.0 + depth * 3.0) * cos(p.y * 20.0 - depth * 2.0);
    pattern += 0.5 * sin(r * 15.0 - angle * 2.0);

    vec3 col = vec3(0.0);
    float intensity = smoothstep(0.0, 1.0, abs(pattern)) * uGlow;
    
    col += vec3(0.1, 0.6, 1.0) * intensity * (1.0 - r * 0.8);
    col += vec3(0.9, 0.2, 0.8) * max(0.0, pattern) * audioBass * 0.5;

    col = clamp(col, 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
