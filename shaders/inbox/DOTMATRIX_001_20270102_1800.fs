/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An anti-aliased LED dot-matrix wave field swells and recedes as intersecting wave trains modulate disc radii.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 36.0, "MIN": 16.0, "MAX": 72.0 }, { "NAME": "uWaveFreq", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uDotContrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 grid = uv * uGridScale;
    vec2 id = floor(grid);
    vec2 f = fract(grid) - 0.5;
    float t = mod(TIME * uSpeed, 8.0);
    float amp = sin(length(id) * 0.2 + t * uWaveFreq) * 0.5 + 0.5;
    amp += pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.4;
    float radius = clamp(pow(amp, uDotContrast) * 0.45, 0.0, 0.46);
    float dotShape = smoothstep(radius, radius - 0.05, length(f));
    vec3 col = mix(vec3(0.0, 0.7, 1.0), vec3(0.9, 0.1, 0.8), amp) * dotShape;
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}
