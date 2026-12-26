/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "High-saturation liquid ribbons warp through multi-stage curl eddies to form sweeping iridescent aurora membranes brimming with sharp contrast across the entire frame.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.8 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float noise(vec2 p) {
    return sin(p.x) * cos(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioMod = shapeAudio(audioBass) * 0.4;

    vec2 p = uv * uScale;
    for(int i = 1; i < 4; i++) {
        float fi = float(i);
        p += vec2(sin(p.y + t * 0.4 + fi) + cos(t * 0.3), cos(p.x - t * 0.5 + fi) - sin(t * 0.2)) * uWarp;
    }

    float wave = sin(p.x + p.y + t + audioMod * 2.0);
    float pattern = abs(sin(p.x * 0.8 - p.y * 0.8 + wave));
    pattern = pow(pattern, 1.5);

    vec3 col1 = vec3(0.02, 0.15, 0.45);
    vec3 col2 = vec3(0.05, 0.85, 0.75);
    vec3 col3 = vec3(0.85, 0.15, 0.65);

    vec3 col = mix(col1, col2, pattern);
    col = mix(col, col3, sin(p.x * 0.5 + t) * 0.5 + 0.5);
    col *= uGlow * (1.0 + audioMod);

    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
