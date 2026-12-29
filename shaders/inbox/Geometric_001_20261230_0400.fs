/*{ "ISFVSN": "2.0", "DESCRIPTION": "Nested recursive polygonal fractal chambers unfold endlessly toward an infinite glowing vanishing point. [Layer4 / Main Visual]", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float z = 0.5 / (r + 0.05) + t * 0.5;
    vec2 st = vec2(sin(a * 4.0), cos(a * 4.0)) * fract(z);
    float d = length(st - 0.5);
    vec3 col = vec3(0.5 + 0.5 * cos(z + uHueShift * 6.28 + vec3(0.0, 2.0, 4.0)));
    col *= uGlow / (d * 10.0 + 0.2);
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
