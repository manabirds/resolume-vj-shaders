/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Dark obsidian quasicrystal tiles lock into an aperiodic five-fold Penrose mosaic bordered by luminous beveled ridges that shimmer as slow phason-shift waves glide across golden-ratio facets.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.0, "MAX": 14.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uGoldMix", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    vec2 p = uv * uScale;
    float ridgeMin = 10.0;
    float s = 0.0;
    
    for (int i = 0; i < 5; i++) {
        float ang = float(i) * 1.25663706 + 0.08 * sin(t * 0.25);
        float w = cos(dot(p, vec2(cos(ang), sin(ang))) * 3.14159265 + t * 0.6);
        s += w;
        ridgeMin = min(ridgeMin, abs(w));
    }
    
    float ridge = smoothstep(0.12, 0.0, ridgeMin);
    vec3 obsidian = vec3(0.02, 0.03, 0.06);
    vec3 cyanGold = mix(vec3(0.02, 0.7, 0.85), vec3(0.95, 0.75, 0.3), uGoldMix);
    
    vec3 col = obsidian + cyanGold * ridge * uGlow * (1.0 + uAudioGain * 0.5);
    col += vec3(1.0) * smoothstep(0.02, 0.0, ridgeMin) * 0.8;
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
