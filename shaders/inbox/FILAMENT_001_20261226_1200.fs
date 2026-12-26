/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Branching plasma filaments and jagged electric arc discharge veins crackle violently across the screen, shedding violet and cyan light against total darkness. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 }, { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float layer3Alpha(vec3 col, float floorLow, float floorHigh) { float lum = dot(col, vec3(0.2126, 0.7152, 0.0722)); return smoothstep(floorLow, floorHigh, lum); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
float noise(vec2 p) { return sin(p.x * 10.0 + p.y * 7.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float high = shapedFft(uAudioHigh, TIME, 1.0);
    float ang = atan(uv.y, uv.x);
    float r = length(uv);
    ang = mod(ang, 6.2831853 / uSymmetry);
    vec2 p = vec2(cos(ang), sin(ang)) * r * uScale + t;
    float n = 1.0 - abs(noise(p));
    float arc = pow(n, uTightness) * (1.0 + high * 2.0);
    vec3 col = vec3(0.5, 0.1, 0.9) * arc + vec3(0.0, 0.8, 1.0) * arc * 0.5;
    col = acesApprox(col);
    float alpha = uAlphaMode ? layer3Alpha(col, 0.02, 0.08) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
