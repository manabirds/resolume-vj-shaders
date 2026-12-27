/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Hollow floating isometric wireframe cubes expand and brighten sequentially as an oblique activation wave sweeps diagonally across a sparse pitch-black lattice. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCellDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uWaveWidth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uFillDropout", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash21(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5 * uDirection, 8.0);
    vec2 p = uv * uCellDensity;
    vec2 ip = floor(p);
    vec2 fp = fract(p) - 0.5;
    float dropout = hash21(ip);
    if (dropout < uFillDropout) {
        gl_FragColor = vec4(0.0);
        return;
    }
    float edge = max(abs(fp.x), abs(fp.y));
    float box = abs(edge - 0.35);
    float aa = max(fwidth(box), 0.0001);
    float wire = 1.0 - smoothstep(0.0, 0.04 + aa, box);
    float wavePos = mod(t * 1.5, 3.0) - 1.5;
    float distToWave = abs((ip.x + ip.y) * 0.25 - wavePos);
    float waveFactor = smoothstep(uWaveWidth, 0.0, distToWave);
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec3 col = mix(vec3(0.0, 0.4, 0.8), vec3(0.8, 0.9, 1.0), waveFactor) * wire * uGlow * (1.0 + audioMod * 2.0);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
