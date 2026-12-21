/*{ "ISFVSN": "2.0", "DESCRIPTION": "Vibrant, high-saturation, dynamic full-frame abstract motion like swirling neon plasma vortexes.", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uAudioMed", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ]}*/
void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
uv *= uScale;
float t = mod(TIME * uSpeed, 8.0) * 0.785398;
float audio = pow(clamp(uAudioMed, 0.0, 1.0), 2.5);
float r = length(uv);
float ang = atan(uv.y, uv.x) + t + r * uSwirl;
float wave = sin(ang * 4.0 + sin(r * 3.0 - t * 2.0));
vec3 col = vec3(0.5 + 0.5 * cos(wave + vec3(0.0, 2.0, 4.0))) * (1.0 + audio);
gl_FragColor = vec4(col, 1.0);
}
