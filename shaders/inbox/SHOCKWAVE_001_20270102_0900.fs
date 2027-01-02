/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Staggered radial blast rings erupt outward across pure black, shattering along jagged Mach-diamond crests edged with crisply separated red, green, and blue chromatic dispersion.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 }, { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }, { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float wavePhase = fract(t * 0.5 - r * 2.0 + audioKick);
    float jag = sin(a * 12.0 + t) * uJaggedness;
    float ringR = wavePhase + jag;
    float ring = smoothstep(0.05, 0.0, abs(r - ringR));
    vec3 col = vec3(0.9, 0.2, 0.3) * smoothstep(0.04, 0.0, abs(r - ringR - uDispersion))
             + vec3(0.1, 0.9, 0.4) * ring
             + vec3(0.2, 0.4, 1.0) * smoothstep(0.04, 0.0, abs(r - ringR + uDispersion));
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, lum), alpha);
}
