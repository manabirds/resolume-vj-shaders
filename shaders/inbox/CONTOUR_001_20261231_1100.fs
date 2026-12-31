/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-thin stacked elevation contours rise in tilted pseudo-3D relief from wide pitch-black margins, carving twin sunken basins and shifting tectonic ridges whose derivative-sharpened isolines brighten along steep escarpments as slow crest migrations redraw the terrain.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float heightField(vec2 p, float t) {
    return sin(p.x + t) * cos(p.y - t) + 0.5 * sin(p.x * 2.0 - t * 1.5) * cos(p.y * 2.0 + t);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float lp = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = lp * 6.2831853;
    float mid = shapeAudio(audioMid);
    
    uv.y += uTilt;
    vec2 p = uv * uScale;
    float h = heightField(p, t);
    
    float val = h * uLevels;
    float fw = fwidth(val);
    float line = abs(fract(val - 0.5) - 0.5) / max(fw, 0.0001);
    float contour = clamp(1.0 - line * 0.5, 0.0, 1.0);
    contour += mid * 0.4;
    
    vec3 col = mix(vec3(0.0, 0.5, 0.8), vec3(1.0, 0.8, 0.2), h * 0.5 + 0.5) * contour;
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? smoothstep(0.02, 0.08, luma) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
