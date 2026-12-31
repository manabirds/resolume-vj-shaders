/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "High-saturation liquid plasma ribbons collide inside triple-nested curl-warped currents, twisting rapidly edge to edge in luminous psychedelic plumes with razor-sharp chromatic contrast.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 cosinePalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) { return a + b * cos(6.2831853 * (c * t + d)); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    float audioM = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    vec2 p = uv * uScale;
    p += vec2(sin(p.y + tCircle.x * uTwist), cos(p.x - tCircle.y * uTwist));
    float wave = sin(p.x * 2.0 + p.y * 2.0 + tCircle.x * 3.0);
    vec3 col = cosinePalette(wave + audioM * 0.5, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
    col *= uGlow;
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
