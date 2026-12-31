/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Interlocking metallic mechanical gears and rotating segmented iris plates enclose a pulsing blue energy fusion core under sharp specular lighting.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float th = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float gear = sin(th * 12.0 + t * 2.0);
    float core = smoothstep(0.4, 0.05, r + gear * 0.05);
    vec3 col = vec3(0.1, 0.6, 1.0) * core * uGlow + vec3(0.8, 0.9, 1.0) * (0.02 / abs(r - 0.3));
    col += vec3(0.2, 0.9, 0.5) * pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
