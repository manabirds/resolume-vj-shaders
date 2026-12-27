/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "An undulating wave of rising and falling 3D isometric voxel cubes features sharp directional shading and glowing neon top facet highlights.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    vec2 gv = fract(uv) - 0.5;
    vec2 id = floor(uv);
    
    float h = sin(id.x * 0.5 + t) * cos(id.y * 0.5 + t) + shapeAudio(uAudioLow) * 0.5;
    float cubeTop = step(abs(gv.x), 0.4) * step(abs(gv.y), 0.4) * (1.0 + h * 0.5);
    
    vec3 col = vec3(0.0, 0.5, 0.9) * cubeTop * uGlow;
    col += vec3(0.1, 0.1, 0.2) * (1.0 - cubeTop);
    
    gl_FragColor = vec4(col, 1.0);
}
