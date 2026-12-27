/*{ "ISFVSN": "2.0", "TYPE": "RENDER", "DESCRIPTION": "[Layer4 / Main Visual] An endless five-fold aperiodic mosaic carved from dark obsidian glass pulses with glowing golden-ratio ridge lines as invisible phason shifts gently reconfigure luminous diamond edges.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.0, "MAX": 14.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uGoldMix", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    uv *= uScale;
    float ridgeMin = 10.0;
    float s = 0.0;
    for (int i = 0; i < 5; i++) {
        float ang = float(i) * 1.25663706 + 0.08 * sin(t * 0.25);
        float w = cos(dot(uv, vec2(cos(ang), sin(ang))) * 3.14159265 + t * 0.6);
        s += w;
        ridgeMin = min(ridgeMin, abs(w));
    }
    vec3 col = vec3(0.02, 0.03, 0.07);
    float seam = smoothstep(0.15, 0.0, ridgeMin);
    vec3 goldCol = vec3(0.96, 0.77, 0.41);
    vec3 cyanCol = vec3(0.02, 0.71, 0.83);
    vec3 ridgeColor = mix(cyanCol, goldCol, uGoldMix);
    col += ridgeColor * seam * uGlow * (1.0 + 0.5 * uAudioGain);
    col += vec3(0.3, 0.2, 0.6) * (0.5 + 0.5 * sin(s));
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
