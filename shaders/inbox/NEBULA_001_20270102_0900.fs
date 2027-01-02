/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Billowing diagonal pillars of ionized emission gas weave behind shadowy cosmic dust silhouettes across a drifting wide-field telescope vista layered with twinkling multi-depth stardust.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "starfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "audioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec2 p = uv * scale + vec2(t * 0.2, t * 0.1);
    float n = 0.0;
    float amp = 0.5;
    for (int i = 0; i < 4; i++) {
        p += sin(p.yx + t * 0.1) * 0.5;
        n += amp * sin(p.x - p.y);
        p *= 1.8;
        amp *= 0.5;
    }
    float audioMod = pow(clamp(audioLow, 0.0, 1.0), 2.5);
    float nebula = pow(abs(n) * density, 2.0);
    vec3 col = mix(vec3(0.05, 0.0, 0.15), vec3(0.0, 0.5, 0.8), nebula);
    col += mix(vec3(0.8, 0.2, 0.5), vec3(1.0, 0.8, 0.2), nebula * 0.5);
    col *= (1.0 + audioMod * 1.5);
    float stars = pow(fract(sin(dot(uv * 50.0, vec2(12.9898, 78.233))) * 43758.5453), 20.0) * starfield;
    col += vec3(stars);
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
