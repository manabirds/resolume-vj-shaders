/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Vertical fluted glass pillars refract shimmering liquid light gradients into iridescent spectral bands that slide gracefully across parallel cylindrical facets.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 }, { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 cosinePalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.2831853 * (c * t + d));
}
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.4, 8.0);
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 0.5;
    float ribX = uv.x * uRibs;
    float ribFrac = fract(ribX) - 0.5;
    float normalX = ribFrac * 2.0;
    float normalY = sqrt(max(0.0, 1.0 - normalX * normalX));
    float refractOffset = normalX * (uRefraction + audioBoost);
    float flowCoord = uv.y * 1.5 + t + refractOffset * uIridescence;
    vec3 col = cosinePalette(flowCoord, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
    float specular = pow(max(0.0, normalY), 8.0) * (0.8 + audioBoost);
    col += vec3(specular);
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
