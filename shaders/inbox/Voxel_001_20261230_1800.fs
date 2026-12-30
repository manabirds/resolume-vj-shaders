/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "An architectural wave of rising and falling 3D isometric cubes features sharp directional shading across an endless grid.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 }, { "NAME": "uHeightAmp", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    
    // Isometric projection mapping
    vec2 isoUv = vec2(uv.x * 1.732 + uv.y, -uv.x * 1.732 + uv.y) * uGridScale;
    vec2 id = floor(isoUv);
    vec2 f = fract(isoUv) - 0.5;
    
    // Undulating sine wave height
    float wave = sin(id.x * 0.5 + t) * cos(id.y * 0.5 + t) * uHeightAmp;
    
    // Cube top surface and edge distance
    float box = max(abs(f.x), abs(f.y));
    float edge = smoothstep(0.35, 0.4, box) * (1.0 - smoothstep(0.42, 0.47, box));
    
    float topFace = 1.0 - smoothstep(0.35, 0.38, box);
    
    vec3 col = vec3(0.0);
    float shade = (sin(id.x + id.y + t) * 0.25 + 0.75) * (wave + 0.5);
    
    col += primaryColor.rgb * topFace * shade;
    col += vec3(0.9, 0.2, 1.0) * edge * uGlow;
    
    // Deep matte background masking
    col *= smoothstep(0.85, 0.3, length(uv));
    col = col / (1.0 + col);
    
    gl_FragColor = vec4(col, 1.0);
}
