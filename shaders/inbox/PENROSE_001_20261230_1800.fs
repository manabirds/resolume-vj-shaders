/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] A 5-fold aperiodic Penrose quasicrystal lattice carved from obsidian glass features glowing golden-ratio ridges folding recursively.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.0, "MAX": 14.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uGoldMix", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 10.0);
    float audio = pow(clamp(audioBass * uAudioGain, 0.0, 1.0), 2.5);

    vec2 p = uv * (uScale + audio * 1.5);
    float s = 0.0;
    float ridgeMin = 10.0;
    
    for (int i = 0; i < 5; i++) {
        float ang = float(i) * 1.256637 + t * 0.1;
        vec2 dir = vec2(cos(ang), sin(ang));
        float w = cos(dot(p, dir) * 3.14159265 + t * 0.3);
        s += w;
        ridgeMin = min(ridgeMin, abs(w));
    }

    float ridge = smoothstep(0.15, 0.0, ridgeMin);
    vec3 col = mix(vec3(0.02, 0.03, 0.07), vec3(0.02, 0.71, 0.83), ridge);
    col = mix(col, vec3(0.96, 0.77, 0.41), ridge * uGoldMix);
    col += vec3(0.31, 0.27, 0.90) * (0.5 + 0.5 * sin(s + t));
    col *= uGlow;
    col = acesApprox(col);

    gl_FragColor = vec4(col, 1.0);
}
