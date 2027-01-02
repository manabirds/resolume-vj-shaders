/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Analytical tilted Voronoi gemstone planes split sweeping virtual beams into razor-sharp refracted spectral caustics and dazzling pinpoint star reflections cascading across crystalline facet bevels.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 6.28 }, { "NAME": "audioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec2 p = uv * scale;
    vec2 n = floor(p);
    vec2 f = fract(p);
    float m = 8.0;
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453);
            o = 0.5 + 0.4 * sin(t + 6.283 * o);
            vec2 r = g + o - f;
            m = min(m, dot(r, r));
        }
    }
    float audioMod = pow(clamp(audioLow, 0.0, 1.0), 2.5);
    vec3 col = vec3(sin(m * 10.0 + hueShift), sin(m * 10.0 + hueShift + 2.09), sin(m * 10.0 + hueShift + 4.18)) * 0.5 + 0.5;
    col *= (1.0 - m) * glow * (1.0 + audioMod);
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = smoothstep(0.02, 0.08, lum);
    gl_FragColor = vec4(col, alpha);
}
