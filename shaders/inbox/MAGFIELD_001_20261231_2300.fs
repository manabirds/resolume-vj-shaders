/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Curved magnetic dipole field lines pulse with flowing luminous energy packets as they bridge twin glowing poles across an immaculate black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 25.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 p1 = vec2(-uPoleDist, 0.0);
    vec2 p2 = vec2(uPoleDist, 0.0);
    float d1 = length(uv - p1);
    float d2 = length(uv - p2);
    float field = abs(1.0 / d1 - 1.0 / d2);
    float audioMod = pow(clamp(audioBass, 0.0, 1.0), 2.5);
    float wave = sin(field * uFieldDensity - t * uPulseRate + audioMod * 3.0);
    float line = abs(wave) / max(fwidth(wave), 1e-4);
    vec3 col = vec3(0.1, 0.6, 1.0) * (1.0 - smoothstep(0.0, 0.3, line)) * uGlow;
    col += vec3(0.8, 0.2, 1.0) * (1.0 - smoothstep(0.0, 0.1, line));
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
