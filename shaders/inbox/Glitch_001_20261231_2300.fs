/*{ "ISFVSN": "2.0", "DESCRIPTION": "Dynamic RGB chromatic split waves and high-speed neon data-streams tear horizontally across the frame in jagged unpredictable data blocks.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float slice = floor(uv.y * 40.0) / 40.0;
    float noise = fract(sin(slice * 12.9898 + t) * 43758.5453);
    if (noise < 0.2 * uGlitchIntensity) {
        uv.x += (fract(noise * 100.0) - 0.5) * 0.2;
    }
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float audioMod = pow(clamp(audioHigh, 0.0, 1.0), 2.5);
    float pattern = sin(p.y * uScale * 10.0 + t * 5.0 + audioMod * 4.0);
    vec3 col = vec3(0.0, 1.0, 0.8) * abs(pattern);
    col.r += sin(p.x * 20.0 + t) * 0.3;
    col.b += cos(p.y * 20.0 - t) * 0.3;
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
