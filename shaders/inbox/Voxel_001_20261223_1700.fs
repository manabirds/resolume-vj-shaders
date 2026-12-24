/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Layer 2 Background: High-speed 3D Isometric Voxel Cube Field with neon edges.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec2 p = uv * uScale;
    p.y += sin(t) * 0.2;
    
    vec2 id = floor(p);
    vec2 f = fract(p) - 0.5;
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float wave = sin(id.x * 0.5 + id.y * 0.5 + t * 2.0) * (0.5 + audioBoost);
    
    float d = length(f);
    float cube = smoothstep(0.4, 0.38, abs(f.x)) * smoothstep(0.4, 0.38, abs(f.y));
    
    vec3 col = vec3(0.05, 0.1, 0.2) + vec3(0.0, 0.8, 1.0) * cube * (wave + 1.0);
    col += vec3(0.8, 0.1, 0.6) * (1.0 - smoothstep(0.0, 0.4, d)) * cube;
    
    gl_FragColor = vec4(col, 1.0);
}
