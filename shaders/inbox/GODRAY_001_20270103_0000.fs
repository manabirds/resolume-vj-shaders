/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Dense atmospheric smoke pierced by sharp volumetric light shafts streams downward through the frame, generating dynamic volumetric depth without external buffers.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv + vec2(uAngle * uv.y, 0.0);
    float theta = atan(p.y - 1.0, p.x);
    float r = length(p - vec2(0.0, 1.0));
    
    float rays = sin(theta * uRayDensity + t * 2.0) * 0.5 + 0.5;
    rays *= pow(max(1.0 - r * 0.5, 0.0), 1.5);
    
    float smoke = sin(p.x * 4.0 + t) * cos(p.y * 4.0 - t) * 0.5 + 0.5;
    float vol = rays * (smoke * uHaze + 0.2) * (1.0 + bass * 1.5);
    
    vec3 col = vec3(0.08, 0.22, 0.45) * vol + vec3(0.6, 0.8, 1.0) * vol * vol;
    col = col / (1.0 + col);
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
