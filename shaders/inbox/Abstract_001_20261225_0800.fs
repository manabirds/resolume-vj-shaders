/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Vibrant high-saturation neon plasma vortex and fluid aurora background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 p = uv * uScale;
    for(int i = 1; i < 4; i++) {
        float fi = float(i);
        p.x += sin(p.y + t * fi + cos(p.x * 1.5)) * 0.5;
        p.y += cos(p.x - t * fi + sin(p.y * 1.5)) * 0.5;
    }
    vec3 col = vec3(0.0);
    col.r += sin(p.x + p.y + t) * 0.5 + 0.5;
    col.g += cos(p.x - p.y - t) * 0.5 + 0.5;
    col.b += sin(p.x * p.y + t * 0.5) * 0.5 + 0.5;
    col *= primaryColor.rgb * uGlow;
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
