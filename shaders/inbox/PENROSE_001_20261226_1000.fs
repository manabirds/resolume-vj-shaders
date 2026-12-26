/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "An aperiodic five-fold Penrose quasicrystal carved from dark obsidian glass tiles catches shimmering chamfered edge reflections as golden-ratio luminescence pulses across its ridges. [Layer4 / Main Visual]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.0, "MAX": 14.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uGoldMix", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioMod = shapeAudio(audioBass) * uAudioGain;

    vec2 p = uv * uScale;
    float s = 0.0;
    float ridgeMin = 10.0;
    
    for (int i = 0; i < 5; i++) {
        float ang = float(i) * 1.25663706 + 0.08 * sin(t * 0.25);
        float w = cos(dot(p, vec2(cos(ang), sin(ang))) * 3.14159265 + t * 0.6 * (mod(float(i), 2.0) * 2.0 - 1.0));
        s += w;
        ridgeMin = min(ridgeMin, abs(w));
    }
    
    float facet = smoothstep(0.0, 0.15, ridgeMin);
    
    vec3 obsidian = vec3(0.02, 0.03, 0.07);
    vec3 cyan = vec3(0.02, 0.71, 0.83);
    vec3 gold = vec3(0.96, 0.77, 0.41);
    
    vec3 ridgeColor = mix(cyan, gold, uGoldMix);
    vec3 col = mix(obsidian, ridgeColor, (1.0 - facet) * uGlow * (1.0 + audioMod));
    col += ridgeColor * pow(1.0 - facet, 3.0) * 0.5;

    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
