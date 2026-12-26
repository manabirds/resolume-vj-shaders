/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric polar oscilloscope standing-wave rings orbit a pristine pitch-black center logo safe zone with audio-reactive amplitude modulation.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.2 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float low = shapeAudio(audioBass);
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    float wave = sin(theta * uHarmonic + t * 2.0) * (uWaveAmp + low * 0.05);
    float ringDist = abs(r - (uCenterGap + 0.15 + wave));
    float line = smoothstep(0.02, 0.005, ringDist);
    vec3 col = primaryColor.rgb * line * (1.0 + low * 1.5);
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * smoothstep(0.02, 0.08, lum), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
