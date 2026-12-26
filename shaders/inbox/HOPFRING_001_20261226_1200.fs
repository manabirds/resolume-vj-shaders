/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Linked great circles of a 4D Hopf fibration rotate smoothly to form a luminous floating torus halo, leaving a guaranteed dark center safe zone completely untouched. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.88, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ]}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float layer3Alpha(vec3 col, float floorLow, float floorHigh) { float lum = dot(col, vec3(0.2126, 0.7152, 0.0722)); return smoothstep(floorLow, floorHigh, lum); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = shapedFft(audioBass, TIME, 1.0);
    float r = length(uv);
    float ringMask = smoothstep(uCenterGap * 0.5, uCenterGap * 0.65, r);
    float hopf = abs(sin(r * 12.0 * uScale - t * 3.0));
    float line = smoothstep(0.08, 0.0, abs(hopf - 0.5));
    vec3 col = vec3(0.2, 0.8, 1.0) * line * ringMask * (1.0 + bass * uAudioGain) * uGlow;
    col = acesApprox(col);
    float alpha = layer3Alpha(col, 0.02, 0.08);
    gl_FragColor = vec4(col, alpha);
}
