/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Thousands of crisp isometric voxel columns rise and descend in rhythmic waves, catching grazing rim illumination on their top and side facets against deep shadows.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    vec2 p = uv * uScale + vec2(0.0, t * 2.0);
    float wave = sin(p.x * 0.5) * cos(p.y * 0.5) * uHeight * (1.0 + shapeAudio(uAudioBass) * 1.5);
    
    vec2 cell = fract(p) - 0.5;
    float box = max(abs(cell.x), abs(cell.y));
    float edge = smoothstep(0.42, 0.48, box);
    
    vec3 col = vec3(0.05, 0.7, 1.0) * edge * (0.5 + wave * 0.5) * uGlow;
    col += vec3(0.8, 0.1, 0.9) * (1.0 - edge) * 0.3;
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
