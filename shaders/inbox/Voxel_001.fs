/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "High-speed 3D Isometric Voxel Cube Field with neon edge shading.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 25.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 isoCoord = vec2(uv.x * 1.732 + uv.y, -uv.x * 1.732 + uv.y) * uScale;
    vec2 id = floor(isoCoord);
    vec2 f = fract(isoCoord);
    
    float audioBoost = shapeAudio(uAudioLow);
    float wave = sin(id.x * 0.5 + id.y * 0.5 + t * 3.0 + tCircle.x) * (0.5 + audioBoost * 1.5);
    
    float edge = step(0.85, max(f.x, f.y));
    vec3 col = vec3(0.0, 0.9, 1.0) * edge * (1.0 + wave);
    col += vec3(1.0, 0.0, 0.5) * (1.0 - edge) * max(0.0, wave);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    gl_FragColor = vec4(col, 1.0);
}
