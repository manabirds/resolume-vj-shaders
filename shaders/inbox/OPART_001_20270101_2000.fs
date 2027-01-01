/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-contrast geometric stripes bend through a simulated spherical magnifying lens to trick the eye.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uBulge", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uArcFreq", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    float t = mod(TIME * speed * 0.5, 8.0) * 0.78539816;
    float bass = shapedFft(audioBass, TIME, 2.0);
    float r = length(uv);
    float bulgeFactor = 1.0 + uBulge * (1.0 - smoothstep(0.0, 0.7, r)) * (1.0 + 0.4 * bass);
    vec2 warpedUv = uv * bulgeFactor;
    float rWarp = length(warpedUv);
    float pattern = sin(rWarp * uArcFreq - t * 3.0);
    float aa = fwidth(pattern);
    float lineMask = smoothstep(0.0, aa * 1.5, abs(pattern) - 0.4);
    vec3 col = mix(vec3(0.9, 0.95, 1.0), vec3(0.0, 0.75, 0.95), lineMask);
    col *= (1.0 - uCenterDim * smoothstep(0.6, 0.0, r));
    col *= uGlow;
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
