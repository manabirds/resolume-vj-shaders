/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A 45-degree rotated isometric wireframe sheet floats over pure black darkness as intersecting acoustic ripples lift and lower its luminous grid intersections. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.785398, 8.0);
    float audioM = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    mat2 rot = mat2(0.7071, -0.7071, 0.7071, 0.7071);
    vec2 p = rot * uv * uScale;
    
    float wave = sin(p.x + t) * cos(p.y - t) * uAmplitude * (1.0 + 1.5 * audioM);
    vec2 grid = abs(fract(p + wave) - 0.5);
    float line = min(grid.x, grid.y);
    
    float wire = smoothstep(0.08, 0.02, line);
    vec3 col = vec3(0.0, 0.7, 1.0) * wire;
    col += vec3(0.8, 0.9, 1.0) * smoothstep(uNodeSize, 0.0, line);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
