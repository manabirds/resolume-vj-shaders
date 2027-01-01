/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] A symmetrical kaleidoscopic mandala tunnel pulls the viewer inward through luminous geometric strata.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uHueStep", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float t = mod(TIME * uSpeed * 0.4, 8.0);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    // Kaleidoscope fold
    float sectors = 6.0;
    theta = mod(theta, 6.2831853 / sectors) - 3.14159265 / sectors;
    vec2 p = vec2(cos(theta), sin(theta)) * r;
    
    // Tunnel z depth
    float z = 0.2 / (r + 0.01) + t;
    vec2 st = p * z;
    
    float pattern = sin(st.x * 10.0 + t) * cos(st.y * 10.0 - t);
    vec3 col = 0.5 + 0.5 * cos(z * uHueStep + vec3(0.0, 2.0, 4.0));
    col *= abs(pattern) * uGlow;
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
