/*{ "ISFVSN": "2.0", "DESCRIPTION": "High-speed 3D isometric voxel wave field with analytical 2.5D projection and neon edge lighting.", "CREDIT": "Expert VJ", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uWaveHeight", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float t = mod(TIME * uSpeed * 0.5, 8.0) * 0.78539816;
    float bass = shapeAudio(uAudioLow);
    
    vec2 isoCoord = vec2(uv.x + uv.y * 2.0, uv.y * 2.0 - uv.x);
    vec2 id = floor(isoCoord);
    vec2 f = fract(isoCoord) - 0.5;
    
    float wave = sin(id.x * 0.5 + t) * cos(id.y * 0.5 + t) * uWaveHeight * (1.0 + bass);
    float edge = max(abs(f.x), abs(f.y));
    
    vec3 col = vec3(0.0);
    if(edge > 0.4) {
        col = vec3(0.0, 0.8, 1.0) * (1.5 + wave);
    } else {
        col = vec3(0.02, 0.02, 0.08) * (wave + 2.0);
    }
    
    col *= uGlow;
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
