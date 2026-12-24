/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Deep-space nebula clouds, ionized gas filaments, and stardust.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv + tCircle * 0.1;
    float n = sin(p.x * 2.0 + tCircle.x) * cos(p.y * 2.0 + tCircle.y);
    float filament = pow(1.0 - abs(n), 3.0) * uDensity;
    
    vec3 col = mix(vec3(0.05, 0.0, 0.2), vec3(0.0, 0.6, 0.9), filament);
    col += vec3(0.9, 0.3, 0.8) * pow(filament, 2.0) * (1.0 + audioMod * 1.5);
    
    float stars = step(0.98, fract(sin(dot(uv, vec2(12.9898, 78.233))) * 43758.5453));
    col += vec3(1.0) * stars * uStarfield;
    
    gl_FragColor = vec4(col, 1.0);
}
