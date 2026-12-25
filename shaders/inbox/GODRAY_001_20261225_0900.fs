/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 lightPos = vec2(uAngle, 1.2);
    vec2 dir = uv - lightPos;
    float theta = atan(dir.y, dir.x);
    float r = length(dir);
    float rays = sin(theta * uRayDensity + t) * 0.5 + 0.5;
    rays *= smoothstep(1.5, 0.0, r) * uHaze;
    vec3 col = vec3(0.1, 0.4, 0.9) * rays;
    col += vec3(0.8, 0.9, 1.0) * rays * shapeAudio(uAudioLow) * 2.0;
    col /= (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
