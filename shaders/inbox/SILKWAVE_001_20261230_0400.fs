/*{ "ISFVSN": "2.0", "DESCRIPTION": "Razor-thin parallel platinum and ice-cyan threads flow horizontally across the black void in silky waves. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.002, "MAX": 0.03 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.05, "MAX": 0.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);
    for(int i=0; i<12; i++) {
        float yOffset = (float(i) - 5.5) * 0.06;
        float wave = sin(uv.x * 4.0 + t + float(i)) * uWaveAmp * (1.0 + audioMod);
        float d = abs(uv.y - (yOffset + wave));
        float intensity = uGlow / (d + 0.001);
        col += vec3(0.8, 0.95, 1.0) * intensity;
    }
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
