/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Majestic volumetric light rays pierce down through swirling atmospheric smoke and dust particles from an unseen upper light source.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float th = atan(uv.y - 0.8, uv.x + uAngle);
    float rays = pow(0.5 + 0.5 * sin(th * uRayDensity + t), 3.0);
    float haze = sin(uv.x * 4.0 + t) * cos(uv.y * 4.0 - t) * uHaze;
    vec3 col = mix(vec3(0.05, 0.1, 0.25), vec3(0.8, 0.9, 1.0), rays * (0.5 + 0.5 * haze));
    col += vec3(0.4, 0.7, 1.0) * pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.8;
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
