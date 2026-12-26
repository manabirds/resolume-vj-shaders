/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "An optical diffraction grating projects vibrant 3-wavelength RGB interference fringes that spread in concentric prismatic halos across a deep black void. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 }, { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float layer3Alpha(vec3 col, float floorLow, float floorHigh) { float lum = dot(col, vec3(0.2126, 0.7152, 0.0722)); return smoothstep(floorLow, floorHigh, lum); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
vec3 spectralDispersion(float x, float disp) { return vec3(sin(x - disp), sin(x), sin(x + disp)) * 0.5 + 0.5; }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float r = length(uv) * uScale - t;
    float low = shapedFft(uAudioLow, TIME, 1.0);
    float high = shapedFft(uAudioHigh, TIME, 1.0);
    float pat = pow(0.5 + 0.5 * cos(r * uSlits + high), uBeamSharpness);
    vec3 col = spectralDispersion(r * uDispersion, 1.2) * pat * (1.0 + low * 2.0) * uGlow;
    col *= smoothstep(uCenterDim, uCenterDim + 0.3, length(uv));
    col = acesApprox(col);
    float alpha = uAlphaMode ? layer3Alpha(col, 0.02, 0.08) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
