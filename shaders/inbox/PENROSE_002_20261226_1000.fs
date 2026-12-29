/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Five-fold aperiodic Penrose rhombs carved from dark obsidian glass glide softly through phason space, catching razor-thin golden-ratio cyan, indigo, and champagne gold bevel ridges. [Layer4 / Main Visual]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.0, "MAX": 14.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uGoldMix", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = uv * uScale;
    float t = mod(TIME * uSpeed, 8.0);
    
    float s = 0.0;
    float ridgeMin = 10.0;
    for (int i = 0; i < 5; i++) {
        float ang = float(i) * 1.25663706 + 0.08 * sin(t * 0.25);
        float w = cos(dot(p, vec2(cos(ang), sin(ang))) * 3.14159265 + t * 0.6);
        s += w;
        ridgeMin = min(ridgeMin, abs(w));
    }
    
    float facets = smoothstep(0.1, 0.0, ridgeMin);
    vec3 col = mix(vec3(0.02, 0.03, 0.07), vec3(0.06, 0.85, 0.95), facets);
    col += vec3(0.95, 0.75, 0.4) * pow(1.0 - ridgeMin, 4.0) * uGoldMix;
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
