/*{ "ISFVSN": "2.0", "DESCRIPTION": "Luminous ionized gas filaments thread through billowing dark dust rifts and pinpoint stardust clusters across a vast deep-space expanse.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ]}*/
precision mediump float;
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = TIME * uSpeed;
    vec2 p = uv + vec2(sin(t * 0.2), cos(t * 0.15)) * 0.2;
    float n = sin(p.x * 3.0 + t) * cos(p.y * 3.0 - t);
    float ridged = pow(1.0 - abs(n), 3.0) * uDensity;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec3 col = 0.5 + 0.5 * cos(6.2831853 * (ridged * 0.3 + vec3(0.0, 0.15, 0.35) + audio * 0.2));
    col *= ridged;
    float stars = step(0.97, fract(sin(dot(uv, vec2(12.9898, 78.233))) * 43758.5453)) * uStarfield;
    col += vec3(stars);
    gl_FragColor = vec4(col, 1.0);
}
