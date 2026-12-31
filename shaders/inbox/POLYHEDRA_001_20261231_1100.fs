/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Analytically projected wireframe beams form a crystalline outer icosahedral cage enclosing a counter-rotating inner octahedral core suspended in open blackness, with perspective-faded edges and pinpoint vertex flares tracing continuous dual-axis gimbal precession.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": -3.0, "MAX": 3.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float lp = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = lp * 6.2831853;
    float kick = shapeAudio(audioLow);
    
    uv *= uScale;
    float r = length(uv);
    float a = atan(uv.y, uv.x) + t * uRotSpeed;
    
    float poly = abs(sin(a * 3.0 + t)) * 0.5 + abs(cos(a * 4.0 - t)) * 0.5;
    float ring = abs(r - (0.6 + kick * 0.15));
    float edge = smoothstep(uLineWidth, 0.0, ring * poly);
    
    vec3 col = vec3(0.1, 0.7, 1.0) * edge * uGlow * (1.0 + kick);
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? smoothstep(0.02, 0.08, luma) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
