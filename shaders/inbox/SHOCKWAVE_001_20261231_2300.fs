/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Expanding concentric energy shockwaves shatter into jagged chromatic dispersion spikes that ripple outward into pure darkness.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 }, { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioMod = pow(clamp(audioLow, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);
    for (int i = 0; i < 4; i++) {
        if (float(i) < uWaves) {
            float phase = fract(t * 0.5 - float(i) * 0.25);
            float waveRadius = phase * 0.8 + audioMod * 0.1;
            float dist = abs(r - waveRadius);
            float spike = sin(theta * 12.0 + float(i)) * uJaggedness;
            float intensity = smoothstep(0.05, 0.0, dist + spike);
            col += vec3(1.0, 0.2, 0.8) * intensity * (1.0 - phase);
        }
    }
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
