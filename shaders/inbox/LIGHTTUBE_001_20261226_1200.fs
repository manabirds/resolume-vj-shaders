/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A wall of vertical architectural LED light tubes glows with pulsating intensity in twin symmetrical columns, leaving a pristine pitch-black vertical corridor down the exact center of the frame for logo protection. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uTubeCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uSegLen", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.2, "MAX": 0.8 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float layer3Alpha(vec3 col, float floorLow, float floorHigh) { float lum = dot(col, vec3(0.2126, 0.7152, 0.0722)); return smoothstep(floorLow, floorHigh, lum); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = shapedFft(uAudioLow, TIME, 1.0);
    float colId = floor((abs(uv.x) - uCenterGap * 0.5) * uTubeCount);
    float inGap = step(abs(uv.x), uCenterGap * 0.5);
    vec3 col = vec3(0.0);
    if (inGap == 0.0 && abs(uv.x) > uCenterGap * 0.5) {
        float tubeX = mod(uv.x, 1.0 / uTubeCount);
        float dX = abs(tubeX - 0.5 / uTubeCount);
        float glide = uv.y * uScale + t * uDirection * (1.0 + bass * 0.5);
        float segWave = abs(fract(glide) - 0.5);
        float tubeShape = smoothstep(0.08, 0.02, dX) * smoothstep(uSegLen, 0.0, segWave);
        vec3 neonColor = mix(vec3(0.1, 0.8, 1.0), vec3(0.8, 0.9, 1.0), sin(colId + t) * 0.5 + 0.5);
        col = neonColor * tubeShape * (1.5 + bass * 2.0) * uGlow;
    }
    col = acesApprox(col);
    float alpha = uAlphaMode ? layer3Alpha(col, 0.02, 0.08) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
