/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "High-speed 3D Isometric Voxel Cube Field.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (3.14159 / 4.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    uv *= uScale;
    uv.y += t * 2.0;
    
    vec2 gv = fract(uv) - 0.5;
    vec2 id = floor(uv);
    
    float audio = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    float h = sin(id.x * 0.5 + id.y * 0.3 + tCircle.x * 2.0) * uHeight + audio;
    
    float box = max(abs(gv.x), abs(gv.y));
    float edge = smoothstep(0.45, 0.48, box);
    
    vec3 col = vec3(0.0, 0.7, 1.0) * (0.5 + h * 0.5);
    col += vec3(1.0, 0.0, 0.8) * edge * (1.0 + audio);
    
    col *= smoothstep(0.5, 0.4, box);
    gl_FragColor = vec4(col, 1.0);
}
