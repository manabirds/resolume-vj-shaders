/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Razor-sharp topographic elevation contour lines ripple outward across a pitch-black expanse, tracing nested geological rings that mimic abstract relief maps under an ethereal moonlight. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float layer3Alpha(vec3 col, float floorLow, float floorHigh) { float lum = dot(col, vec3(0.2126, 0.7152, 0.0722)); return smoothstep(floorLow, floorHigh, lum); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
float noise2D(vec2 p) { return sin(p.x * 3.1415) * cos(p.y * 3.1415); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.y += uv.x * uTilt;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float mid = shapedFft(uAudioMid, TIME, 1.0);
    vec2 p = uv * uScale + vec2(cos(t * 0.5), sin(t * 0.5));
    float h = noise2D(p) + 0.5 * noise2D(p * 2.0 - t);
    float f = fract(h * uLevels + t);
    float d = abs(f - 0.5) / max(fwidth(h * uLevels), 0.0001);
    float line = smoothstep(1.2, 0.1, d);
    vec3 col = mix(vec3(0.0, 0.7, 0.9), vec3(1.0, 0.8, 0.2), h);
    col *= line * (1.0 + mid * 1.5);
    col = acesApprox(col);
    float alpha = uAlphaMode ? layer3Alpha(col, 0.02, 0.08) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
