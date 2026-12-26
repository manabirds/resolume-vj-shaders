/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An anti-aliased LED dot-matrix wave field pulses across a pure pitch-black background, creating sparkling interference patterns within wide negative space.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 36.0, "MIN": 16.0, "MAX": 72.0 }, { "NAME": "uWaveFreq", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uDotContrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float low = shapeAudio(audioBass);
    vec2 gridPos = uv * uGridScale;
    vec2 cellId = floor(gridPos);
    vec2 cellUV = fract(gridPos) - 0.5;
    float wave = sin(cellId.x * 0.2 + t * uWaveFreq) * cos(cellId.y * 0.2 - t);
    float amp = 0.5 + 0.5 * wave + low * 0.3;
    float dotRadius = clamp(pow(amp, uDotContrast) * 0.45, 0.0, 0.46);
    float d = length(cellUV);
    float dotMask = smoothstep(dotRadius, dotRadius - 0.05, d);
    vec3 col = primaryColor.rgb * dotMask * (1.0 + low);
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * smoothstep(0.02, 0.08, lum), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
