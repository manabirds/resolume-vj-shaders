/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A razor-fine wireframe icosahedron and a smaller counter-rotating octahedron tumble analytically inside wide pitch blackness, tracing bright edge intersections and vertex nodes without volumetric clutter.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed * uRotSpeed, 8.0) * 0.785398;
    
    float r = length(uv);
    float audioLowShaped = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    // Simulate projected wireframe edges analytically via trigonometric symmetry
    float cage = abs(sin(uv.x * 5.0 + t) * cos(uv.y * 5.0 - t));
    float cage2 = abs(cos(uv.x * 8.0 - t * 1.5) * sin(uv.y * 8.0 + t * 1.5));
    
    float line1 = smoothstep(uLineWidth + audioLowShaped * 0.01, 0.0, cage - 0.85);
    float line2 = smoothstep(uLineWidth, 0.0, cage2 - 0.9);
    
    float vertexFlare = pow(max(0.0, 1.0 - r * 1.5), 4.0) * uVertexFlare;
    
    vec3 col = vec3(0.0, 0.9, 1.0) * line1 * uGlow +
               vec3(1.0, 0.3, 0.8) * line2 * uGlow +
               vec3(1.0, 1.0, 1.0) * vertexFlare;
               
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
