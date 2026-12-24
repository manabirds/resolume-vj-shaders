/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Vibrant swirling neon plasma vortex and iridescent liquid aurora waves", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "vortexSwirl", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "flowScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.8, 0.0, 1.0, 1.0] } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    a += r * vortexSwirl - t;
    vec2 p = vec2(cos(a), sin(a)) * r * flowScale;
    
    float wave = sin(p.x + t) * cos(p.y - t) + sin(r * 5.0 - t * 2.0);
    vec3 col = primaryColor.rgb * abs(wave) * glowIntensity;
    col += vec3(sin(wave + hueShift * 6.28), cos(wave * 2.0), sin(r * 4.0 + t)) * 0.5;
    
    gl_FragColor = vec4(col, 1.0);
}
