/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "An aperiodic mosaic of obsidian tiles features interlocking golden ridges that catch cyan and champagne light reflections across the screen.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.0, "MAX": 14.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uGoldMix", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    vec2 p = uv * uScale;
    
    float s = 0.0;
    float ridgeMin = 10.0;
    for (int i = 0; i < 5; i++) {
        float ang = float(i) * 1.256637;
        float w = cos(dot(p, vec2(cos(ang), sin(ang))) * 3.141593 + t);
        s += w;
        ridgeMin = min(ridgeMin, abs(w));
    }
    
    float ridge = smoothstep(0.15, 0.0, ridgeMin) * uGlow;
    vec3 col = mix(vec3(0.02, 0.03, 0.07), vec3(0.0, 0.7, 0.8), ridge);
    col += vec3(0.96, 0.77, 0.41) * ridge * uGoldMix;
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
